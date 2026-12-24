class Solution {
public:
    int minFlips(int a, int b, int c) {
        string aDigits = binary(a);
        string bDigits = binary(b);
        string cDigits = binary(c);
        size_t width = max(aDigits.size(), max(bDigits.size(), cDigits.size()));
        // Zeros in front give all three texts the same length, so their columns line up.
        aDigits.insert(0, width - aDigits.size(), '0');
        bDigits.insert(0, width - bDigits.size(), '0');
        cDigits.insert(0, width - cDigits.size(), '0');

        int flips = 0;
        for (size_t i = 0; i < width; i++) {
            int x = aDigits[i] - '0';
            int y = bDigits[i] - '0';
            int z = cDigits[i] - '0';
            int ones = x + y;
            int cost = 0;  // A 1 is already there.
            if (z == 0) {
                cost = ones;  // Both digits must end as 0, so every 1 is flipped.
            } else if (ones == 0) {
                cost = 1;  // A 1 is needed and neither digit is one.
            }
            flips += cost;
        }
        return flips;
    }

private:
    string binary(int n) {
        string digits;
        while (n > 0) {
            digits.push_back(static_cast<char>('0' + n % 2));
            n /= 2;
        }
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
