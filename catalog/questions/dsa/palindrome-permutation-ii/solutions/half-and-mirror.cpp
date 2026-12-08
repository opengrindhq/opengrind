#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generatePalindromes(string s) {
        map<char, int> half;
        for (char c : s) half[c]++;
        string middle;
        int odd = 0;
        for (auto& entry : half) {
            int k = entry.second;
            if (k % 2 == 1) {
                odd++;
                middle = string(1, entry.first);
            }
            entry.second = k / 2;
        }
        vector<string> result;
        if (odd > 1) return result;
        string left;
        build(half, s.size() / 2, left, middle, result);
        return result;
    }

private:
    void build(map<char, int>& half, size_t target, string& left, const string& middle, vector<string>& result) {
        if (left.size() == target) {
            string reversed(left.rbegin(), left.rend());
            result.push_back(left + middle + reversed);
            return;
        }
        for (auto& entry : half) {
            if (entry.second == 0) continue;
            entry.second--;
            left.push_back(entry.first);
            build(half, target, left, middle, result);
            left.pop_back();
            entry.second++;
        }
    }
};
