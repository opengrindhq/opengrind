## Check every subarray

Multiplying looks like the work here, but the products grow huge. A hundred values of a billion make a number with about 900 digits.

We never need the product itself, only whether it is even. One even factor makes the whole product even. Without one, every factor is odd, and so is the product. So the question becomes: how many subarrays hold at least one even number?

The simple way tries them all. Pick a start and read to the right. Once an even number is in, every longer subarray from this start counts too.

The picture below runs this on `nums = [5, 4, 7, 9, 2, 3]`. The grid has a cell for every subarray: row is where it starts, column is where it ends. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 16, and it is correct because every start and every end is tried. But each start reads the rest of the list again. With 100,000 numbers, that is about 5 billion reads. This is O(n²) time and O(1) space, which is too slow.

## Count from the odd run

Count the subarrays by where they end instead. At position `i`, exactly `i + 1` subarrays end, one for each start from 0 to `i`. Which of them have an odd product?

Only those made of odd numbers alone. They must start inside the unbroken run of odd numbers that ends here. Call its length the odd run. Each start inside it gives one all-odd subarray, so there are exactly as many as the run is long.

Every other start lies at or before the last even number, so its subarray holds that number. That makes `i + 1 - odd_run` subarrays to add.

The run is easy to keep up to date. An odd number makes it one longer, and an even number sets it to 0.

The picture below runs this on the same list. Watch the grid: each step settles a whole column. The crossed-out cells at the bottom are as many as the odd run is long.

<figure data-figure="odd-run-walk"></figure>

Counting what we don't want and taking it away from all there are is called complement counting.

### Why nothing is missed

Every subarray ends at exactly one position, so it sits in exactly one column. Each column adds its even products and nothing else. So none is missed, and none is counted twice.

Counting from the even numbers instead is where it goes wrong. It is tempting to add, for each even number, all the subarrays that hold it. On `nums = [2, 2]` that gives 4, because the whole list is counted once for each 2. The answer is 3.

### Two details in the code

Negative numbers can be odd too. In C++, Java and JavaScript, `-3 % 2` is `-1`, so testing for odd with `x % 2 == 1` misses it. On `nums = [-3]` that mistake returns 1, but the answer is 0. Comparing with 0 works in every language.

The total can be large. With 100,000 even numbers it is 5,000,050,000, which doesn't fit in 32 bits. Use `long long` in C++ and `long` in Java.

### Cost

Each number is read once with constant work, so this takes O(n) time. Only the odd run and the total are stored, so it takes O(1) space.
