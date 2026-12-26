using namespace std;

class Solution {
public:
    long long factorial(int n) {
        if (n == 0) {
            return 1;
        }
        int smaller = n - 1;
        long long rest = factorial(smaller);
        long long product = n * rest;
        return product;
    }
};
