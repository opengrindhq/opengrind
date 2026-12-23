You are given `folder`, a list of folder paths. A path such as `/app/log` names the folder `log` inside the folder `/app`.

Folder `A` is a **subfolder** of folder `B` if `A` begins with `B` followed by a slash. It may be any number of levels down: `/app/log/old` is a subfolder of `/app`.

Remove every folder that is a subfolder of another folder in the list. Return the folders that are left, in any order.

<figure data-figure="question"></figure>

A folder's parent may be missing from the list. That alone doesn't remove the folder.

## Constraints

- `1 <= folder.length <= 4 * 10^4`
- `2 <= folder[i].length <= 100`
- `folder[i]` is one or more parts, each a slash followed by one or more characters. It never ends with a slash.
- `folder[i]` contains only lowercase English letters, digits and `/`.
- All the paths are different.
