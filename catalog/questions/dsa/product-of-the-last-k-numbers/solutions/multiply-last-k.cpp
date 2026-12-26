#include <vector>
using namespace std;

class ProductOfNumbers {
    vector<int> stream;  // every number added

public:
    ProductOfNumbers() {}

    void add(int num) {
        stream.push_back(num);
    }

    int getProduct(int k) {
        int product = 1;
        for (size_t i = stream.size() - k; i < stream.size(); i++) {
            product *= stream[i];
        }
        return product;
    }
};
