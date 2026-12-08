#include <vector>
using namespace std;

class ProductOfNumbers {
    // prefix.back() is the product of the numbers added since the last zero.
    vector<long long> prefix;

public:
    ProductOfNumbers() : prefix{1} {}

    void add(int num) {
        if (num == 0) {
            prefix = {1};
        } else {
            prefix.push_back(prefix.back() * num);
        }
    }

    int getProduct(int k) {
        // A window longer than the numbers since the last zero holds the zero.
        if (k >= (int)prefix.size()) return 0;
        return (int)(prefix.back() / prefix[prefix.size() - 1 - k]);
    }
};
