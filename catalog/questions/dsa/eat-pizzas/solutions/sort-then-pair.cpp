#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeight(vector<int>& pizzas) {
        vector<int> ranked = pizzas;
        sort(ranked.begin(), ranked.end(), greater<int>());
        int days = ranked.size() / 4;
        int oddDays = (days + 1) / 2;
        int top = 0;  // the heaviest pizza not yet used
        long long total = 0;
        // Plan all the odd days, then all the even days.
        for (int day = 0; day < days; day++) {
            if (day >= oddDays) {
                top++;  // an even day spends one pizza above its gain
            }
            int gain = ranked[top];
            top++;
            total += gain;
        }
        return total;
    }
};
