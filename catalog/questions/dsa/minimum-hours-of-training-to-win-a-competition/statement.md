You are about to enter a contest. You start with `initial_energy` energy and `initial_experience` experience.

You face `n` opponents in a fixed order, numbered from `0`. Opponent `i` has `energy[i]` energy and `experience[i]` experience. To beat an opponent, you need strictly more energy and strictly more experience than they have. A tie in either one loses.

A win costs you `energy[i]` energy and gives you `experience[i]` experience. Then you meet the next opponent.

<figure data-figure="question"></figure>

All training happens before the contest. Each hour raises either your starting energy by 1 or your starting experience by 1.

Return the fewest hours of training that let you beat all `n` opponents. Return `0` if you need none.

## Constraints

- `energy.length` equals `experience.length`
- `1 <= energy.length <= 100`
- `1 <= initial_energy <= 100`
- `1 <= initial_experience <= 100`
- `1 <= energy[i] <= 100`
- `1 <= experience[i] <= 100`
