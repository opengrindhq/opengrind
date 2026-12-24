## Keep the nonzero entries with their positions

A dot product is one loop: multiply the two numbers at each position and add the products. The hard part is the vector. It can hold 100,000 numbers, nearly all of them zero.

The simplest class keeps the whole list and runs that loop on every call. The sums are right. But it stores every zero, and each call multiplies all of them again. A vector with 100 useful numbers still costs 100,000 multiplications a call.

None of that work can matter. A zero times anything is zero, so a position where `nums` holds 0 never adds to the sum, whatever `vec` holds there. We can leave it out once, when the object is made.

What we keep needs care. A value alone isn't enough, because it must later meet the number at its own position in `vec`. So keep a pair for each nonzero value: its position and the value.

The picture below builds the entries for the first example. Watch what each zero leaves behind: nothing.

<figure data-figure="keep"></figure>

Now a call needs only the entries. For each one, read `vec` at the entry's position, multiply, and add to the total. `vec` is a plain list, so reading one position takes a single step.

The picture below runs the call. Watch the arrow jump from position 0 to position 3.

<figure data-figure="multiply"></figure>

Storing only the entries that aren't zero, with their positions, is called a sparse representation. It pays off most when the same object is used again. The picture below makes one object and calls it twice.

<figure data-figure="again"></figure>

### Why it's correct

Every position falls in one of two groups. If `nums` holds 0 there, its product is 0, and leaving it out changes nothing. If not, there is exactly one entry for it, and that entry reads `vec` at the same position. So the total is the full sum.

`vec` can still hold a 0 where an entry points. That product is 0, and adding it is harmless.

The trap is dropping the positions to save more space. Then the only way left to pair the numbers is by their order. The picture below runs that mistake on `nums = [0, 8, 0, 7]` and `vec = [9, 0, 3, 0]`, where the answer is 0.

<figure data-figure="no-positions"></figure>

### Cost

Let `n` be the length of the vector and `k` the number of nonzero values in it. Making the object reads every number once, so it is O(n) time. Each call does one multiplication for each entry, so it is O(k) time.

The entries take O(k) space. If nothing is zero, `k` equals `n`, and the pairs take about twice the room of the plain list. The class is worth it only when most of the vector is zero.
