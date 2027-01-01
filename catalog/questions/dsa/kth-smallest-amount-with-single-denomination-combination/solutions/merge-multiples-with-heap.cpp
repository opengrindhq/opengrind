#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long findKthSmallest(vector<int>& coins, int k) {
        // The heap holds the next multiple of each coin, so its smallest entry is the next amount to make.
        using Entry = pair<long long, long long>;
        priority_queue<Entry, vector<Entry>, greater<Entry>> heap;
        for (int coin : coins) heap.push({coin, coin});
        long long last = 0;
        int taken = 0;
        while (true) {
            auto [value, coin] = heap.top();
            heap.pop();
            long long following = value + coin;
            heap.push({following, coin});
            if (value != last) {  // an amount two coins share comes out twice in a row
                taken++;
                last = value;
                if (taken == k) return value;
            }
        }
    }
};
