#include <utility>
#include <vector>
using namespace std;

class StockSpanner {
    // Each entry is (price, span it covers). Prices strictly decrease from bottom to top.
    vector<pair<int, int>> stack;

public:
    StockSpanner() {}

    int next(int price) {
        int span = 1;
        // Runs that today covers are absorbed into today's run, so they are never needed again.
        while (!stack.empty() && stack.back().first <= price) {
            int days = stack.back().second;
            stack.pop_back();
            span += days;
        }
        stack.push_back({price, span});
        return span;
    }
};
