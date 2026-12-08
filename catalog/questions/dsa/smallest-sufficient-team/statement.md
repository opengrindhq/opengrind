A project needs a list of skills, `req_skills`. You also have a list of people. The entry `people[i]` lists the skills that person `i` has.

A team is a set of people who together have every required skill: each required skill is known by at least one person on the team.

Return the indices of a team with as few people as possible. Any smallest team is accepted, and the indices may come back in any order. It is guaranteed that a team covering every skill exists.

## Constraints

- `1 <= req_skills.length <= 16`
- `1 <= req_skills[i].length <= 16`
- `req_skills[i]` consists of lowercase English letters.
- All the strings of `req_skills` are unique.
- `1 <= people.length <= 60`
- `0 <= people[i].length <= 16`
- `1 <= people[i][j].length <= 16`
- `people[i][j]` consists of lowercase English letters.
- All the strings of `people[i]` are unique.
- Every skill in `people[i]` is also in `req_skills`.
- It is guaranteed that a sufficient team exists.
