#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(string s) {
        vector<int> counts(26, 0);
        for (char letter : s) counts[letter - 'a']++;
        vector<int> odds, evens;
        for (int count : counts) {
            if (count == 0) continue;  // this letter isn't in s
            if (count % 2 == 1) odds.push_back(count);
            else evens.push_back(count);
        }
        vector<int> differences;
        for (int odd : odds) {
            for (int even : evens) {
                int difference = odd - even;
                differences.push_back(difference);
            }
        }
        return *max_element(differences.begin(), differences.end());
    }
};
