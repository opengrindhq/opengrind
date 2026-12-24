class Solution {
public:
    int countDigitOne(int n) {
        long long total = 0;
        long long place = 1;
        while (place <= n) {
            long long cycle = place * 10;  // this place runs through 0 to 9 once per cycle
            long long high = n / cycle;  // the digits above this place: complete rounds
            long long digit = (n / place) % 10;  // the digit in this place
            long long low = n % place;  // the digits below this place
            long long full = high * place;
            long long last = 0;
            if (digit > 1) {
                last = place;
            } else if (digit == 1) {
                last = low + 1;
            }
            total += full + last;
            place = cycle;
        }
        return (int)total;
    }
};
