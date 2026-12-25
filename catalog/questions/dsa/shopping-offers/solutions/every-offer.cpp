#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int shoppingOffers(vector<int>& price, vector<vector<int>>& special, vector<int>& needs) {
        int result = cheapest(price, special, needs);
        return result;
    }

private:
    // Least total for exactly the pieces in `left`.
    int cheapest(const vector<int>& price, const vector<vector<int>>& special, const vector<int>& left) {
        int n = price.size();
        int singly = 0;
        for (int i = 0; i < n; i++) singly += price[i] * left[i];
        int best = singly;
        for (const auto& offer : special) {
            bool fits = true;
            for (int i = 0; i < n; i++) {
                if (left[i] < offer[i]) { fits = false; break; }
            }
            if (!fits) continue;
            vector<int> rest(n);
            for (int i = 0; i < n; i++) rest[i] = left[i] - offer[i];
            int after = cheapest(price, special, rest);  // what the pieces still needed cost
            int total = offer[n] + after;
            best = min(best, total);
        }
        return best;
    }
};
