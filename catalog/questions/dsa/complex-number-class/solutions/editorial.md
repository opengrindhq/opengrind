The object holds two integers, and most of the methods are one line each. The hard part is `multiply`. Each new part needs both old parts, and one of the signs is easy to get wrong.

## Multiply by adding copies

Store the real part and the imaginary part as two integers. `plus` adds real to real and imaginary to imaginary. `print` joins the two parts with ` + i` between them.

For `multiply`, we can use the adding we already have. Multiplying by 2 + 3i means two copies of the number, plus three copies of the number times i.

What does "times i" do? Take 3 + i. Three times i is 3i, so the real part becomes the imaginary part. Then i times i is −1, so the imaginary part comes back as a real −1. The result is −1 + 3i: the parts trade places, and the old imaginary part changes sign. We call this a turned copy.

The picture below runs this on the `multiply` call of the last example. Watch what a turned copy does to the real part.

<figure data-figure="copies"></figure>

When a given part is negative, the code flips the signs of its copy and adds as many copies as the part's size.

This is correct, but the work grows with the numbers. Multiplying by 10,000 + 10,000i takes 20,000 rounds of adding. That is O(|real| + |imag|) time for one `multiply` and O(1) space.

## Store two integers and update them in place

Adding 3 to a sum twice is just 3 × 2. So each group of copies becomes two products, one for each part. That makes four products in all, and no loop.

They are the four you get by multiplying out the brackets:

`(a + ib)(c + id) = ac + i·ad + i·bc + i·i·bd`

Since `i·i` is −1, the last product is real and is taken away. The new real part is `ac - bd`. The new imaginary part is `ad + bc`.

The picture below fills in the four products on the same call. The colour of a product shows which new part it goes to.

<figure data-figure="products"></figure>

### Store last

`multiply` changes the object, so the order of the lines matters. If we store the new real part first, the imaginary part is then built from the wrong number. On the test `times-i`, 2 + 3i times i should print `-3 + i2`. Storing too soon prints `-3 + i-3`. So work out both new parts first, and only then store them.

### Every call together

The next picture makes all four calls of the last example. `plus` may change either part with no such care, because the two sums never mix.

<figure data-figure="whole-run"></figure>

`print` always writes ` + i`, whatever the sign. The parts 7 and −2 give `7 + i-2`. A zero part is written too, as in `-26 + i0`.

### Why it's correct

The four products are every pairing of an old part with a given part, so nothing is missing. Those with one i can only be imaginary. The other two are real, one of them with a minus sign. And all four read the old parts, because nothing is stored until the end.

### Cost

`plus` does two additions. `multiply` does four products, one addition and one subtraction. `print` writes two integers of at most ten digits. So every call is O(1) time, and the object keeps two integers, which is O(1) space.
