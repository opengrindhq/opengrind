#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNumberOfAlloys(int n, int k, int budget, vector<vector<int>>& composition, vector<int>& stock, vector<int>& cost) {
        long long top = *max_element(stock.begin(), stock.end());
        long long best = 0;
        for (auto& machine : composition) {
            long long low = 0, high = top + budget + 1;
            while (high - low > 1) {
                long long mid = (low + high) / 2;
                if (affordable(machine, stock, cost, budget, mid)) low = mid;
                else high = mid;
            }
            best = max(best, low);
        }
        return (int)best;
    }

private:
    bool affordable(const vector<int>& machine, const vector<int>& stock, const vector<int>& cost, int budget, long long count) {
        long long total = 0;
        for (size_t j = 0; j < machine.size(); j++) {
            long long missing = count * machine[j] - stock[j];
            if (missing > 0) {
                total += missing * cost[j];
                if (total > budget) return false;
            }
        }
        return true;
    }
};
