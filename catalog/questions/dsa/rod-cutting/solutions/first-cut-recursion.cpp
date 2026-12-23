#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(int length, vector<int>& price) {
        return sell(price, length);
    }

private:
    // The most money a rod of `size` inches can make.
    int sell(const vector<int>& price, int size) {
        if (size == 0) {
            return 0;
        }
        int most = 0;
        for (int k = 1; k <= size; k++) {  // k is the length of the first piece
            int rest = size - k;
            int first = price[k - 1];
            int after = sell(price, rest);  // the most the rest can make
            int total = first + after;
            most = max(most, total);
        }
        return most;
    }
};
