A state gives each vehicle a registration number. A number has four parts separated by spaces, for example `ST 01 AB 1234`. The picture shows one number from the first example, with the districts, letters and digits it is made from.

<figure data-figure="question"></figure>

- The first part is the state's two-letter code. It is the same for every vehicle.
- The second part is a district code: exactly two digits, and a leading zero is allowed.
- The third part is a series: two capital letters. Each is one of the first `letters` letters of the alphabet, and the two letters may be the same.
- The last part is a four-digit number, with leading zeros kept.

Every digit of a district code and of the four-digit number must be one of the values in `digits`. A digit may be used again and again.

Each district has one district code of its own, and no two districts share a code. A district that cannot get a code of its own issues no numbers.

Two registration numbers are different when they differ in any position. Return the largest number of different registration numbers the state can issue, with the district codes chosen as you like.

## Constraints

- `1 <= districts <= 100`
- `1 <= letters <= 26`
- `1 <= digits.length <= 10`
- `0 <= digits[i] <= 9`, and no digit appears twice
