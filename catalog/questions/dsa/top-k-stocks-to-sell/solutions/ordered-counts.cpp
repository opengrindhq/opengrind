#include <algorithm>
#include <map>
#include <string>
using namespace std;

class StockBoard {
    map<string, int> priceOf;  // stock -> its newest price
    map<int, int> count;       // price -> how many stocks hold it now, in price order
public:
    StockBoard() {}

    void update(string name, int price) {
        // Take the stock off its old price before it joins the new one.
        auto it = priceOf.find(name);
        if (it != priceOf.end()) {
            int old = it->second;
            if (--count[old] == 0) count.erase(old);
            it->second = price;
        } else {
            priceOf[name] = price;
        }
        count[price]++;
    }

    long long query(int k) {
        long long total = 0;
        int left = k;
        for (auto it = count.rbegin(); it != count.rend() && left > 0; ++it) {
            int p = it->first;
            int held = it->second;
            int take = min(held, left);
            total += (long long)p * take;
            left -= take;
        }
        return total;
    }
};
