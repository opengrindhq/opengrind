## Mask the base and count up

A block such as `192.168.1.6/30` doesn't say where it starts. The address given can be anywhere inside it. The `/30` can also cut an octet in the middle, so the dots are no help.

The plain way is to build the whole list in the constructor. Go through every address there is and keep those whose first `p` bits match. But IPv4 has about 4.3 billion addresses, and a `/0` block holds all of them. The caller may ask for only two.

We need the first address, the point to stop, and a cheap way to get from one address to the next.

### Turn four octets into one number

The dots are only a way of writing. Under them, an address is one 32-bit number, and the next address is that number plus 1.

The picture below joins the octets. Watch `base` move left to make room for each new octet.

<figure data-figure="one-number"></figure>

This also settles what comes after `10.0.0.255`. Adding 1 carries into the next octet by itself, and we get `10.0.1.0`. A counter that only touches the last octet returns `0.0.0.256` on the test `whole-internet-walk`.

### Find the first address

The first `p` bits are the same in every address of the block. The other `32 - p` bits are called the **host bits**, and they take every value.

The lowest address is the one whose host bits are all 0. To get it, make a **bit mask**: a number with a 1 at each bit to keep and a 0 at each bit to clear. Then `base & mask` keeps the fixed bits and clears the rest.

The picture below does this for our block. Watch the last two bits.

<figure data-figure="first-address"></figure>

### Count up

With the host bits at 0, adding 1 again and again takes them through every value. The iterator stores two numbers. `cur` is the next address to return. `end` is `cur` plus the block's size, one past the last address.

<figure data-figure="count-up"></figure>

### Why it is correct

There are `2^(32 - p)` ways to fill the host bits. Read as numbers, they are 0, 1, 2 and so on, with no gap. So the block is one unbroken range that starts at the masked address. We return each number in it once, from lowest to highest.

### Two ways to go wrong

The first is to start at the address given. The count is still right, so the bug is easy to miss. The picture below shows it on the same block: two addresses never come out, and two belong to the next block. The test `unmasked-host-bits` catches it too.

<figure data-figure="start-at-given"></figure>

The second is to keep the size in 32 bits. A `/0` block holds `2^32` addresses, one more than the largest unsigned 32-bit number. In Java, `1 << 32` as an `int` is 1. Then `has_next` says false far too early on `slash-0-start`. Use 64-bit integers in C++ and Java. In JavaScript, `&` works on signed 32-bit numbers, so our code rounds `base` down to a multiple of the size instead. That clears the same bits.

### Cost

The constructor reads one short string. Each call does a fixed amount of work, however large the block is. That is O(1) time per call. Only `cur` and `end` are stored, so it is O(1) space.
