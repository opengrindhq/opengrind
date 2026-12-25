#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generatePalindromes(string s) {
        map<char, int> counts;
        for (char ch : s) counts[ch]++;
        map<char, int> half;
        string middle;
        int odd = 0;
        for (auto& [ch, count] : counts) {
            int pairs = count / 2;
            half[ch] = pairs;
            if (count % 2 == 1) {
                odd++;
                middle = string(1, ch);
            }
        }
        vector<string> result;
        if (odd > 1) return result;
        size_t target = s.size() / 2;
        string left;
        build(half, target, left, middle, result);
        return result;
    }

private:
    void build(map<char, int>& half, size_t target, string& left, const string& middle, vector<string>& result) {
        if (left.size() == target) {
            string right(left.rbegin(), left.rend());
            string palindrome = left + middle + right;
            result.push_back(palindrome);
            return;
        }
        string choices;
        for (auto& [ch, copies] : half) {
            if (copies > 0) choices.push_back(ch);
        }
        for (char ch : choices) {
            half[ch]--;
            left.push_back(ch);
            build(half, target, left, middle, result);
            left.pop_back();
            half[ch]++;
        }
    }
};
