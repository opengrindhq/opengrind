#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, int x) {
        deque<int> maxes;  // positions whose values fall from front to back
        long long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < (int)a.size(); right++) {
            int value = a[right];
            total += value;
            // No larger than value, and it leaves sooner.
            while (!maxes.empty() && a[maxes.back()] <= value) maxes.pop_back();
            maxes.push_back(right);
            int size = right - left + 1;
            long long high = a[maxes.front()];
            // Raising every element in the window to its largest costs this much.
            long long cost = size * high - total;
            while (cost > x) {
                total -= a[left];
                if (maxes.front() == left) maxes.pop_front();
                left++;
                size--;
                high = a[maxes.front()];
                cost = size * high - total;
            }
            best = max(best, size);
        }
        return best;
    }
};
