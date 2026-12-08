You are about to enter a contest. You start with `initial_energy` energy and `initial_experience` experience.

You face `n` opponents in a fixed order, numbered from `0`. Opponent `i` has `energy[i]` energy and `experience[i]` experience. To beat an opponent you need strictly more energy and strictly more experience than they have. A win gives you `experience[i]` more experience and costs you `energy[i]` energy. Then you move on to the next opponent.

Before the contest you may train. Each hour, you can raise your starting energy by 1 or your starting experience by 1.

Return the fewest hours of training that let you beat all `n` opponents.

## Constraints

- `energy.length` equals `experience.length`
- `1 <= energy.length <= 100`
- `1 <= initial_energy <= 100`
- `1 <= initial_experience <= 100`
- `1 <= energy[i] <= 100`
- `1 <= experience[i] <= 100`
