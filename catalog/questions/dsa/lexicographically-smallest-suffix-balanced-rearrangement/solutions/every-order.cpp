#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    string letters;
    vector<int> left;
    size_t length = 0;

    bool isGood(const string& order, int k) {
        vector<int> counts(letters.size(), 0);
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            counts[letters.find(order[i])]++;
            int gap = *max_element(counts.begin(), counts.end()) - *min_element(counts.begin(), counts.end());
            if (gap > k) return false;
        }
        return true;
    }

    string place(const string& order, int k) {
        if (order.size() == length) return isGood(order, k) ? order : "";
        for (size_t i = 0; i < letters.size(); i++) {
            if (left[i] > 0) {
                left[i]--;
                string found = place(order + letters[i], k);
                left[i]++;
                if (!found.empty()) return found;
            }
        }
        return "";
    }

public:
    string balancedRearrangement(string s, int k) {
        letters = s;
        sort(letters.begin(), letters.end());
        letters.erase(unique(letters.begin(), letters.end()), letters.end());
        left.assign(letters.size(), 0);
        for (char c : s) left[letters.find(c)]++;
        length = s.size();
        string found = place("", k);
        return found.empty() ? "-1" : found;
    }
};
