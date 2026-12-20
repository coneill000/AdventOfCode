# Initial Impressions
In an attempt to make the environment easier to set up, I decided to use Visual Studio for programming this challenge.
This might have been a mistake, since I wasn't a big fan of that IDE and didn't have much time to customize it accordingly.
I kept hitting ENTER out of habit for autocomplete, but it always took me to the next line instead.
I probably spent half an hour on it before realizing that it probably was a waste of time. 

As for the language itself, I feel pretty ambivalent. It wasn't difficult to pick up, but I do find it kind of verbose(?).
I don't love the look of the opening/closing nature, but it's probably something I'd get used to if I kept programming with it.
Also, for the first bit, I didn't realize I could make a console application and was fully about to make a UI for this exercise.

The puzzle was fairly simple, and I ended up coding a direct translation of the pseudocode logic I made to test it.
Basically, since "(" means going up one floor and "(" means going down one floor, you just needed to find the number of each and subtract them to get the final floor.
The second part just needed extra code that kept track of when this sum went below zero.
I ended up adding the second part of the puzzle onto the first, but now that I'm looking at other solutions, I'm thinking I should have separated it.

# Optimizations
* Using functions or classes. I don't know if this would really speed up the timing, but it would make things look nicer
* An array instead of a string? Mainly for the indexing aspect to handle part 2. 
* Not necessarily an optimization but I had an idea to solve it using reflection somehow? Like ignoring pairs "()" since that means no change in final position. Idk if this makes sense

# Other Solutions
* Why didn't I think of trying bitwise operations? That would definitely speed things up and makes a lot of sense given the structure of the input
* Once again, would probably want to refactor and use functions/classes
* `floor < 0` I don't know if < is more optimal than =, but probably does capture more potential errors
* Didn't think too much about optimizing the file reading part but that also makes sense