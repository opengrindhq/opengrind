#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // A string's count: how many copies of its smallest letter it has.
    static int smallestFrequency(const string& s) {
        char smallest = *min_element(s.begin(), s.end());
        int count = (int)std::count(s.begin(), s.end(), smallest);
        return count;
    }

public:
    vector<int> numSmallerByFrequency(vector<string>& queries, vector<string>& words) {
        // tally[k] is how many words have count k. Strings are at most 10 long; slot 11 stays 0.
        vector<int> tally(12, 0);
        for (const string& word : words) {
            int fWord = smallestFrequency(word);
            tally[fWord]++;
        }
        // bigger[k] is how many words have a count greater than k.
        vector<int> bigger(12, 0);
        for (int k = 10; k >= 0; k--) {
            int above = k + 1;
            bigger[k] = bigger[above] + tally[above];
        }
        vector<int> answer;
        for (const string& query : queries) {
            int fQuery = smallestFrequency(query);
            answer.push_back(bigger[fQuery]);
        }
        return answer;
    }
};
