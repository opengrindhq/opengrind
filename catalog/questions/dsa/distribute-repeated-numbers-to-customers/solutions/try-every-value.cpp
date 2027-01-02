#include <algorithm>
#include <functional>
#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
    map<int, int> stock;  // copies left of each value
    vector<int> orders;

    bool place(int i) {
        if (i == (int)orders.size()) {
            return true;
        }
        set<int> tried;
        for (auto& entry : stock) {
            int have = entry.second;
            // Values with the same copies left are interchangeable: try each count once.
            if (have >= orders[i] && tried.insert(have).second) {
                entry.second -= orders[i];
                if (place(i + 1)) {
                    return true;
                }
                entry.second += orders[i];
            }
        }
        return false;
    }

public:
    bool canDistribute(vector<int>& nums, vector<int>& quantity) {
        stock.clear();
        for (int x : nums) {
            stock[x]++;
        }
        orders = quantity;
        sort(orders.begin(), orders.end(), greater<int>());
        return place(0);
    }
};
