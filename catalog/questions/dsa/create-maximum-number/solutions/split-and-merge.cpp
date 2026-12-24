#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> maxNumber(vector<int>& nums1, vector<int>& nums2, int k) {
        vector<int> best;
        int m = nums1.size(), n = nums2.size();
        for (int take1 = max(0, k - n); take1 <= min(m, k); take1++) {
            vector<int> pick1 = bestOfLength(nums1, take1);
            vector<int> pick2 = bestOfLength(nums2, k - take1);
            vector<int> candidate = mergeDigits(pick1, pick2);
            if (best < candidate) best = candidate;
        }
        return best;
    }

    static vector<int> bestOfLength(const vector<int>& digits, int length) {
        int spare = (int)digits.size() - length;
        vector<int> stack;
        for (int d : digits) {
            while (spare > 0 && !stack.empty() && stack.back() < d) {
                stack.pop_back();
                spare--;
            }
            stack.push_back(d);
        }
        stack.resize(length);
        return stack;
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
