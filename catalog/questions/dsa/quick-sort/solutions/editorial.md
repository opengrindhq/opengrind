## Quick sort, smaller side first

Every value has one final position, but you can't see it by looking at the value alone. It depends on how many values are smaller.

The plain way finds the smallest value left, puts it next, and repeats. Each placed value costs a look at everything left. For 20,000 values that is about 200 million looks. All that work settles one value at a time, and what it saw about the others is forgotten.

### One pass places one value and splits the rest

Quick sort places one value too, but keeps what it learns on the way. Take the last value of the list and call it the **pivot**. Look at each other value once, and gather the ones smaller than the pivot at the front. Then put the pivot right after them.

Now the pivot is in its final place: everything before it is smaller, and nothing after it is. The rest is split as well. A value before the pivot never needs comparing with one after it. So each side is a separate, shorter list to sort the same way.

The picture below runs this on the third example. `j` is the value being looked at, and `i` is the next free spot for a smaller one. Watch the blue group grow at the front while the orange one is pushed back.

<figure data-figure="one-pass"></figure>

Splitting a list around a pivot is called **partitioning**. Sorting the two parts separately makes this a divide and conquer method.

### Every pass together

The next picture shows the same run with one row for each pass. Blue and orange cells were looked at in that pass, and white ones were left alone. Later passes work on short pieces only, and each green column never changes again.

<figure data-figure="every-pass"></figure>

### Why it's correct

During a pass, the values before `i` are smaller than the pivot, and those from `i` up to `j` are not. A swap keeps both true. So when `j` has seen the whole piece, `i` is exactly where the pivot belongs. A piece of one value or none is in order already, and every pass leaves shorter pieces, so the sorting ends.

The trap is a value equal to the pivot. It isn't smaller, so it stays after the pivot. Code that builds one list of smaller values and one of larger values puts it in neither. On `[5, 1, 5, 2, 5, 1, 3]` that code loses some of the 5s.

### The slow case

The picture below sorts a list that is already in order. The last value is always the largest, so one side is empty and the other is only one shorter.

<figure data-figure="already-sorted"></figure>

Six values took 15 looks here, and 8 in the mixed list. The gap grows quickly with length. A list of equal values is just as slow, because none is smaller than the pivot.

This is also why the code recurses into the shorter side and loops over the longer one. A call that sorts both sides by recursion would go as deep as the list is long on ordered input. Here a recursive call never gets more than half of the piece it came from, so calls can't pile up.

### Cost

One pass looks at each value of its piece once. When pivots split the pieces well, there are about log n rounds of halving, each looking at up to n values. That is O(n log n) time, and it is also the average on values in random order. On ordered or equal values it is O(n²).

The passes swap inside one list. The calls waiting on each other number at most log n, so the sort itself needs O(log n) space. The copy that is returned takes O(n) more, and it is there so the input stays unchanged.
