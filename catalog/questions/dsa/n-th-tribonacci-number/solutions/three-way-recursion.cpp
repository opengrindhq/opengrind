using namespace std;

class Solution {
public:
    int tribonacci(int n) {
        if (n == 0) return 0;
        if (n <= 2) return 1;  // terms 1 and 2 are both 1
        int third = tribonacci(n - 1);
        int second = tribonacci(n - 2);
        int first = tribonacci(n - 3);
        int total = first + second + third;
        return total;
    }
};
