using namespace std;

class Solution {
public:
    int tribonacci(int n) {
        // third runs two terms past the answer and can pass the int range, so keep the sums in 64 bits.
        long long first = 0, second = 1, third = 1;  // terms 0, 1 and 2
        for (int term = 0; term < n; term++) {  // first stands on this term
            long long total = first + second + third;
            first = second;
            second = third;
            third = total;
        }
        return (int)first;
    }
};
