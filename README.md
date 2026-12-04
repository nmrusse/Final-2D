# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. I had a really hard time setting up my kick mechanic. My Player was interacting with the kickable items but instead of flying across the screen they would just instantly dissapear. After a long time of checking all of my code and items, I found that the issue was actually in my Kickleft and Kickright components. I had my _kickamount vector set to new Vector3(5f, 8f, 0f); but my Kickleft and Kickright did not match those values. I had to change the values for my Kick Attack script in my Inspector. I drove myself crazy over this issue for so long not realzing the solution was so simple. After setting my values to (-5, 8, 0) and (5,8,0) the collision worked perfectly. 

### Milestone 2

I had an issue with my explosion VFX that the TAs and the professor helped me with. Every time my cat kicked a kickable object, it would explode and disappear, but many pink squares would come out of the explosion and float around the screen without dissipating. I tried checking the kickable objects and found no issue. I then began examining my explosion VFX prefab, and nothing seemed out of the ordinary. After asking for help in class, we discovered that my prefab had a particle system installed even though it wasn't necessary. We removed the particle system and updated my prefab, and my issue went away.

I had another issue with some of my HUD text as well. My HUD components seemed to automatically have the Final Points text placed in the slots where the in-game point counters were supposed to appear, so I got a little tripped up on where to put everything. I found that my GameOverDialogue had the final points laid out in the Game Over script, which led me to transfer my other point tracker to my main HUD script.



## Playtesting Reports
### Milestone 1
#### Report 1

I liked how cute it was decorated but maybe separate the stuff a bit more just because I struggled in existing where I spawned also your missing some of the things needed such as the kick but I think you knew that already.

#### Report 2
Environment is well set up but the kick speed could be a little too powerful. Clock and checklist both worked for the 2 items

### Milestone 2
#### Report 1
There could be a longer time limit, make objectives more clear. The game is easy to navigate and its fun.

#### Report 2
The game is fun but the timer could be bigger. The art and atmopshere is nice. The game was challenging but not impossible

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)