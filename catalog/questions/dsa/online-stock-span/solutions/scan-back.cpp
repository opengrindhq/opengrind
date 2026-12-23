#include <vector>
using namespace std;

class StockSpanner {
    vector<int> prices;

public:
    StockSpanner() {}

    int next(int price) {
        prices.push_back(price);
        int span = 0;
        int i = (int)prices.size() - 1;
        while (i >= 0 && prices[i] <= price) {
            span += 1;
            i -= 1;
        }
        return span;
    }
};
