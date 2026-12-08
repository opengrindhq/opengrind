using namespace std;

class Solution {
public:
    int tribonacci(int n) {
        // The newest term can pass the int range after the last step, so keep the sums in 64 bits.
        long long first = 0, second = 1, third = 1;
        for (int i = 0; i < n; i++) {
            long long next = first + second + third;
            first = second;
            second = third;
            third = next;
        }
        return (int)first;
    }
};
