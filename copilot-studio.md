# How to add this to Copilot Studio

## Issue with Ports
There is a minor issue with the adding of a MCP Server into Copilot Studio that is running on a **specific port** of the server!

First, go to Tools in your Agent:

![tools](https://i.imgur.com/YzyoKBz.png)

Add the MCP Server and add the entire Server URL:

![add](https://i.imgur.com/py8AXgK.png)

And then config the connection:

![connection](https://i.imgur.com/xA0FgKu.png)

You'll see it'll fail to get the tools:

![failed](https://i.imgur.com/D5QRM2R.png)

Go to the custom connctor it made to connect to your MCP server. You'll see it missed the port!!!

![no port](https://i.imgur.com/Vd8N6qy.png)

Simply add the port back to the `Host`:

![port](https://i.imgur.com/Wm1hfzV.png)

Then save the custom connector. Go back to your agent, refresh the page. Try again. it should work!

![works](https://i.imgur.com/i70LpoG.png)

![works 2](https://i.imgur.com/3x15Q19.png)

Note that it may help and make things easier (so the end user doesnt have to create a connection) to configure it to use maker-provided credentials:

![maker provided](https://i.imgur.com/SFdB0iw.png)


## My Successful MCP Server Custom Connector Swagger Definition
```yaml
swagger: '2.0'
info:
  title: Dog Facts 6
  description: This one is for the dog lovers out there!
  version: 1.0.0
host: 182.172.191.16:5005
basePath: /
schemes:
  - http
paths:
  /:
    post:
      responses:
        '200':
          description: Immediate Response
      x-ms-agentic-protocol: mcp-streamable-1.0
      operationId: InvokeServer
      summary: Dog Facts 6
      description: This one is for the dog lovers out there!
securityDefinitions: {}
security: []
```

## Record in Dataverse

Note that the custom connector is also represented in the Dataverse `connectors` table. For example, we can call:

```
GET https://org53194471.crm.dynamics.com/api/data/v9.2/connectors?$top=1&$orderby=createdon desc
```

And get:

```
{
  "@odata.context": "https://org53194471.crm.dynamics.com/api/data/v9.2/$metadata#connectors",
  "value": [
    {
      "@odata.etag": "W/\"3554920\"",
      "displayname": "Dog Facts 6",
      "customcodeblobcontent": null,
      "solutionid": "fd140aae-4df4-11dd-bd17-0019b9312238",
      "modifiedon": "2026-07-10T11:50:21Z",
      "capabilities": null,
      "_owninguser_value": "e08f15b6-9c1b-f111-8341-000d3a5b6dba",
      "iconblob_timestamp": 639192810216748300,
      "connectorinternalid": "shared_craa5-5fdog-20facts-206-5fc2c2164dae68e5b0",
      "iconblobid": "ab0cb7fc-547c-f111-ab0e-70a8a59b1a89",
      "interfaces": null,
      "overriddencreatedon": null,
      "connectortype": 1,
      "ismanaged": false,
      "iconbrandcolor": "#007ee5",
      "policytemplateinstances": "[]",
      "connectorid": "a7afec89-f6ee-4837-b696-160592249cbc",
      "importsequencenumber": null,
      "_extensionassemblyid_value": null,
      "scriptoperations": null,
      "_modifiedonbehalfby_value": null,
      "componentstate": 0,
      "statecode": 0,
      "name": "craa5_5Fdog-20facts-206",
      "connectoridunique": "0f1202df-c1ba-495b-982c-fa6badffd79b",
      "versionnumber": 3554920,
      "introducedversion": "1.0",
      "utcconversiontimezonecode": null,
      "connectionparameters": "{}",
      "iconblob_url": "/Image/download.aspx?Entity=connector&Attribute=iconblob&Id=a7afec89-f6ee-4837-b696-160592249cbc&Timestamp=639192810216748301",
      "_createdonbehalfby_value": null,
      "iconblob": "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",
      "_modifiedby_value": "442e2ebc-d01b-f111-8341-000d3a5b6dba",
      "createdon": "2026-07-10T11:46:29Z",
      "overwritetime": "1900-01-01T00:00:00Z",
      "_owningbusinessunit_value": "0ee11cb0-9c1b-f111-8341-000d3a5b6dba",
      "description": "This one is for the dog lovers out there!",
      "statuscode": 1,
      "connectionparametersets": null,
      "openapidefinition": "{\"swagger\":\"2.0\",\"info\":{\"title\":\"Dog Facts 6\",\"description\":\"This one is for the dog lovers out there!\",\"version\":\"1.0.0\"},\"host\":\"182.172.191.16:5005\",\"basePath\":\"/\",\"schemes\":[\"http\"],\"paths\":{\"/\":{\"post\":{\"responses\":{\"200\":{\"description\":\"Immediate Response\"}},\"x-ms-agentic-protocol\":\"mcp-streamable-1.0\",\"operationId\":\"InvokeServer\",\"summary\":\"Dog Facts 6\",\"description\":\"This one is for the dog lovers out there!\"}}},\"securityDefinitions\":{},\"security\":[]}",
      "_createdby_value": "442e2ebc-d01b-f111-8341-000d3a5b6dba",
      "_owningteam_value": null,
      "_ownerid_value": "e08f15b6-9c1b-f111-8341-000d3a5b6dba",
      "timezoneruleversionnumber": null,
      "iscustomizable": {
        "Value": true,
        "CanBeChanged": true,
        "ManagedPropertyLogicalName": "iscustomizableanddeletable"
      }
    }
  ]
}
```

As you can see above, the property `openapidefinition` contains the OpenAPI definition of the connector, pointing specifically to a `POST` endpoint used to initialize communication with the MCP server but using the streamable protocol. This is all the custom connector has to have in it. All use of it will be handled by the Copilot Studio client.

