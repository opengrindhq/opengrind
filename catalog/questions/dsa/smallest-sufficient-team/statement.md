A project needs every skill in the list `req_skills`. You also have a list of people, where `people[i]` lists the skills that person `i` has.

A team is a group of people who have every required skill between them. Each required skill must be known by at least one person on the team.

Return the indices of a team with as few people as possible. If several teams are that small, return any one of them. The indices may be in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= req_skills.length <= 16`
- `1 <= req_skills[i].length <= 16`
- `req_skills[i]` consists of lowercase English letters.
- All the strings of `req_skills` are different.
- `1 <= people.length <= 60`
- `0 <= people[i].length <= 16`, so a person may have no skills.
- `1 <= people[i][j].length <= 16`
- `people[i][j]` consists of lowercase English letters.
- All the strings of `people[i]` are different.
- Every skill in `people[i]` is also in `req_skills`.
- All the people together have every required skill, so a team always exists.
