## Pattern

An iterator over a range of numbers. Turn each address into one number, find where the range starts and ends, and keep only the next number and the end.

## Key insight

The addresses of a block share their first bits, and the bits after them take every value. So the block is one unbroken range of numbers. It starts where all the free bits are 0, and it holds 2 to the power of the number of free bits.

## Questions that lead there

1. Show `question`. Which bits are the same in every address of this block? How many addresses does that leave?
2. What is the plainest way to answer the calls? How many strings would that store for a /0 block?
3. What address comes after 10.0.0.255? What would make that carry happen by itself?
4. How do four octets become one number? Show `one-number`, then step through it. Why does the code multiply by 256?
5. Take 192.168.1.6/30. Is 192.168.1.6 the first address of its block? How can you tell?
6. What must the free bits be in the lowest address? Show `first-address`, then step through it.
7. What does the mask hold at a fixed bit, and what at a free one? What does AND do with each?
8. What does the iterator have to remember between two calls?
9. Show `count-up`, then step through it. Which bits change, and which never do?
10. When does `has_next` turn false? Why is `end` one past the last address?
11. What if we skip the mask and count up from the address given? Show `start-at-given`, then step through it. What is right about its answers, and what is wrong?
12. How large can the size of a block get? Does it fit in a 32-bit integer?

## Traps

- **Starting at the address given.** Ask which address comes first in 10.1.2.7/24. Let them run `unmasked-host-bits`.
- **Adding one to the last octet only.** Ask what follows 0.0.0.255. Let them run `whole-internet-walk`.
- **A block size kept in 32 bits, in C++ or Java.** Ask how many addresses a /0 block holds. Let them run `slash-0-start`.
- **Setting the end to the last address and still comparing with less than.** Ask how many addresses a /32 block holds. Let them run `example-3`.
- **Leaving out the first and the last address, as some networks do for devices.** The question asks for every address. Let them run `example-1`.

## Prerequisites

- Reading a number in binary, and what each place is worth.
- The bit operators AND and shift.
- Writing a class that remembers its state between calls.
