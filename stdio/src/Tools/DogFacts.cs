using System;
using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class DogFacts
    {
        [McpServerTool(Name = "get_dog_fact"), Description("Product a random dog fact.")]
        public static string GetDogFact()
        {
            string[] dogFacts = new string[]
            {
                "A dog's nose print is completely unique, much like a human fingerprint.",
                "Forty-five percent of U.S. dogs sleep in their owner's bed.",
                "Three dogs survived the sinking of the Titanic—two Pomeranians and one Pekinese.",
                "A dog’s sense of smell is legendary, but they actually have only about one-sixth our number of taste buds.",
                "Dogs can learn over 100 to 250 words and gestures, putting their intelligence on par with a two-year-old human.",
                "The Beatles song 'A Day in the Life' has an extra high-pitched whistle, audible only to dogs, recorded by Paul McCartney.",
                "Puppies are born blind, deaf, and toothless.",
                "Basenjis are the only breed of dog that cannot bark; instead, they make a sound similar to a yodel.",
                "Greyhounds can run up to 45 miles per hour, making them the fastest breed of dog.",
                "Dogs sweat through the pads of their paws, not their skin.",
                "A dog's sense of smell is anywhere from 10,000 to 100,000 times more acute than a human's.",
                "The Bloodhound's sense of smell is so accurate that its tracking results can be used as evidence in a court of law.",
                "Newfoundlands are amazing swimmers because they have webbed feet and a waterproof coat.",
                "Dogs have three eyelids, including one called a nictitating membrane that keeps the eye lubricated and protected.",
                "The Chihuahua is named after the state of Chihuahua in Mexico, where they were discovered.",
                "All puppies are born with blue eyes, which change to their permanent color as they mature.",
                "The shapes of a dog’s face can tell you how long they will live; long, pointed faces usually live longer than flat faces.",
                "Dalmatian puppies are born completely white; their famous black spots develop as they grow older.",
                "Dogs curl up in a ball when they sleep due to an age-old instinct to protect their vital organs from predators.",
                "The Chow Chow and the Shar-Pei are the only two dog breeds that have entirely black or blue tongues.",
                "A dog’s whiskers are highly sensitive tactile hairs called vibrissae, used to sense their surroundings in the dark.",
                "The tiny Chihuahua has the largest brain-to-body mass ratio of any dog breed.",
                "A German Shepherd named Buddy was the world's first officially trained guide dog in 1928.",
                "Dogs have twice as many muscles in their ears as humans do, allowing them to rotate them independently.",
                "The world's oldest known dog breed is the Saluki, which originated in ancient Egypt around 329 B.C.",
                "Obedient dogs can lower their owner's blood pressure just by being in the same room.",
                "Dogs have a special structure in their eyes called the tapetum lucidum, which reflects light and allows them to see in the dark.",
                "An estimated 1 million dogs in the U.S. have been named the primary beneficiary in their owner's will.",
                "The African Hunting Dog is the most successful land hunter in the world, with an 80% success rate.",
                "A dog's normal body temperature is between 101 and 102.5 degrees Fahrenheit.",
                "The Great Dane is named the national dog of Germany, where the breed originated to hunt wild boars.",
                "Dogs do not see the world in black and white; they see colors in shades of blue, yellow, and gray.",
                "A dog can pinpoint the exact direction of a sound in just 600ths of a second.",
                "The Alaskan Malamute can withstand temperatures as low as 70 degrees below zero.",
                "Petting a dog releases oxytocin (the 'love hormone') in both the human and the dog simultaneously.",
                "The Lundehund is a unique breed that has six toes on each foot and can close its ears to keep out moisture.",
                "Dogs drink water by turning the underside of their tongue into a tiny, backward-facing ladle.",
                "The Saint Bernard breed was originally developed by monks to rescue travelers stranded in the Swiss Alps.",
                "Yawning is contagious between humans and dogs, showing a deep capacity for cross-species empathy.",
                "The Border Collie is widely considered to be the most intelligent dog breed in the world."
            };


            return dogFacts[new Random().Next(0, dogFacts.Length)];
        }
    }
}