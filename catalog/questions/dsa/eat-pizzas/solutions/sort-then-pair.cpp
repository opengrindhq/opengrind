#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeight(vector<int>& pizzas) {
        vector<int> ranked = pizzas;
        sort(ranked.rbegin(), ranked.rend());
        int days = ranked.size() / 4;
        int oddDays = (days + 1) / 2;
        int evenDays = days / 2;
        long long total = 0;
        for (int i = 0; i < oddDays; i++) {
            total += ranked[i];
        }
        // Each even day spends one heavier pizza and gains the next one down.
        for (int j = 0; j < evenDays; j++) {
            total += ranked[oddDays + 1 + 2 * j];
        }
        return total;
    }
};
