#include <vector>
#include <algorithm>
#include <functional>
using namespace std;

class Solution {
public:
    vector<int> maxNumber(vector<int>& nums1, vector<int>& nums2, int k) {
        vector<int> best, pick1, pick2;
        int m = nums1.size(), n = nums2.size();
        for (int take1 = 0; take1 <= min(m, k); take1++) {
            int take2 = k - take1;
            if (take2 > n) continue;
            combinations(nums1, take1, 0, pick1, [&]() {
                combinations(nums2, take2, 0, pick2, [&]() {
                    vector<int> candidate = mergeDigits(pick1, pick2);
                    if (best < candidate) best = candidate;
                });
            });
        }
        return best;
    }

    // Calls use() once for every way to take `take` digits in order. The pick is empty again at the end.
    static void combinations(const vector<int>& digits, int take, int start, vector<int>& pick, const function<void()>& use) {
        if ((int)pick.size() == take) {
            use();
            return;
        }
        for (int at = start; at < (int)digits.size(); at++) {
            pick.push_back(digits[at]);
            combinations(digits, take, at + 1, pick, use);
            pick.pop_back();
        }
    }

    static vector<int> mergeDigits(const vector<int>& a, const vector<int>& b) {
        vector<int> out;
        size_t i = 0, j = 0;
        while (i < a.size() || j < b.size()) {
            bool takeA = lexicographical_compare(b.begin() + j, b.end(), a.begin() + i, a.end());
            if (takeA) out.push_back(a[i++]);
            else out.push_back(b[j++]);
        }
        return out;
    }
};
