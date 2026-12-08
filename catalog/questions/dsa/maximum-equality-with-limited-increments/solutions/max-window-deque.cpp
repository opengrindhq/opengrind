#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, int x) {
        deque<int> maxes;
        long long total = 0;
        int best = 0, left = 0;
        for (int right = 0; right < (int)a.size(); right++) {
            total += a[right];
            while (!maxes.empty() && a[maxes.back()] <= a[right]) maxes.pop_back();
            maxes.push_back(right);
            while ((long long)(right - left + 1) * a[maxes.front()] - total > x) {
                total -= a[left];
                if (maxes.front() == left) maxes.pop_front();
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
