#include <algorithm>
#include <climits>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& basket1, vector<int>& basket2) {
        map<int, int> count1, count2;
        for (int cost : basket1) { count1[cost]++; count2[cost]; }
        for (int cost : basket2) { count2[cost]++; count1[cost]; }
        vector<int> fromFirst, fromSecond;
        for (const auto& entry : count1) {
            int cost = entry.first, inFirst = entry.second, inSecond = count2[cost];
            if ((inFirst + inSecond) % 2 != 0) return -1;
            int half = (inFirst + inSecond) / 2;
            for (int t = half; t < inFirst; t++) fromFirst.push_back(cost);
            for (int t = half; t < inSecond; t++) fromSecond.push_back(cost);
        }
        long long cheapest = min(count1.begin()->first, count2.begin()->first);
        long long detour = 2 * cheapest;
        long long best = LLONG_MAX;
        vector<int>& order = fromSecond;  // sorted, so next_permutation reaches every order
        do {
            long long total = 0;
            for (size_t i = 0; i < order.size(); i++) {
                total += min((long long)min(fromFirst[i], order[i]), detour);
            }
            best = min(best, total);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
