class Solution {
public:
    int bitwiseComplement(int n) {
        // 0 is written as a single 0, but the steps below would find no bit to flip.
        if (n == 0) return 1;
        int power = 1;
        while (power <= n) power <<= 1;  // the smallest power of two above n
        int mask = power - 1;  // a run of ones, one for each bit of n
        int answer = n ^ mask;
        return answer;
    }
};
