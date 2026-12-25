#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fullBloomFlowers(vector<vector<int>>& flowers, vector<int>& people) {
        vector<int> starts, ends;
        for (const auto& flower : flowers) {
            starts.push_back(flower[0]);
            ends.push_back(flower[1]);
        }
        sort(starts.begin(), starts.end());
        sort(ends.begin(), ends.end());
        vector<int> answer;
        answer.reserve(people.size());
        for (int t : people) {
            int started = countAtMost(starts, t);
            int ended = countBelow(ends, t);  // a flower that ends on day t is still in bloom
            int inBloom = started - ended;
            answer.push_back(inBloom);
        }
        return answer;
    }

private:
    // How many of the sorted days are at or before t. upper_bound does the same search.
    static int countAtMost(const vector<int>& days, int t) {
        int lo = 0, hi = days.size();  // days before lo count, days from hi on don't
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (days[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // How many of the sorted days are before t. lower_bound does the same search.
    static int countBelow(const vector<int>& days, int t) {
        int lo = 0, hi = days.size();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (days[mid] < t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
};
