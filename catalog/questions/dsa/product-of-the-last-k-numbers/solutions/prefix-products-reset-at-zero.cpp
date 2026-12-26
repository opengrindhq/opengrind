#include <vector>
using namespace std;

class ProductOfNumbers {
    // prefix[i] is the product of the first i numbers added since the last zero.
    vector<long long> prefix;

public:
    ProductOfNumbers() : prefix{1} {}

    void add(int num) {
        if (num == 0) {
            prefix = {1};  // nothing can be divided out of 0, so start again
        } else {
            prefix.push_back(prefix.back() * num);
        }
    }

    int getProduct(int k) {
        int start = (int)prefix.size() - 1 - k;  // how many numbers since the last zero come before the window
        if (start < 0) return 0;  // the window reaches back to the zero
        long long newest = prefix.back();
        long long before = prefix[start];  // the product of everything before the window
        return (int)(newest / before);
    }
};
