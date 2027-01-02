#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNumberOfAlloys(int n, int k, int budget, vector<vector<int>>& composition, vector<int>& stock, vector<int>& cost) {
        long long best = 0;
        for (int i = 0; i < k; i++) {
            long long makes = 0;
            while (true) {
                long long count = makes + 1;
                long long total = price(composition[i], stock, cost, count);
                if (total > budget) break;
                makes = count;
            }
            best = max(best, makes);
        }
        return (int)best;
    }

private:
    long long price(const vector<int>& machine, const vector<int>& stock, const vector<int>& cost, long long count) {
        long long total = 0;
        for (size_t j = 0; j < machine.size(); j++) {
            long long missing = count * machine[j] - stock[j];
            if (missing > 0) total += missing * cost[j];
        }
        return total;
    }
};
