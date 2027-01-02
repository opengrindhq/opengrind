You are given an array of integers `arr`. Arrange its elements around a circle, in any order you like.

Every two elements next to each other have a gap: the absolute difference between them. The last element is next to the first, so that gap counts too.

<figure data-figure="question"></figure>

Return the largest total the gaps around the circle can have.

With two elements, their gap counts twice, once each way around. A single element is its own neighbour, so the answer is `0`. Values may repeat.

## Constraints

- `1 <= arr.length <= 5000`
- `1 <= arr[i] <= 10^5`
