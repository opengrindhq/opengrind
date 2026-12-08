#include <algorithm>
#include <map>
#include <string>
using namespace std;

class StockBoard {
    map<string, int> priceOf;
    map<int, int> counts;
public:
    StockBoard() {}

    void update(string name, int price) {
        auto it = priceOf.find(name);
        if (it != priceOf.end()) {
            int old = it->second;
            if (--counts[old] == 0) counts.erase(old);
            it->second = price;
        } else {
            priceOf[name] = price;
        }
        counts[price]++;
    }

    long long query(int k) {
        long long total = 0;
        int left = k;
        for (auto it = counts.rbegin(); it != counts.rend() && left > 0; ++it) {
            int take = min(it->second, left);
            total += (long long)it->first * take;
            left -= take;
        }
        return total;
    }
};
