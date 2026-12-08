#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // How many copies of the smallest letter the string has.
    static int smallestFrequency(const string& s) {
        char smallest = *min_element(s.begin(), s.end());
        return (int)count(s.begin(), s.end(), smallest);
    }

public:
    vector<int> numSmallerByFrequency(vector<string>& queries, vector<string>& words) {
        // tally[k] is how many words have exactly k copies of their smallest letter. Strings are at most 10 long.
        vector<int> tally(12, 0), bigger(12, 0);
        for (const string& w : words) {
            tally[smallestFrequency(w)]++;
        }
        // bigger[k] is how many words have a count greater than k.
        for (int k = 10; k >= 0; k--) {
            bigger[k] = bigger[k + 1] + tally[k + 1];
        }
        vector<int> answer;
        for (const string& q : queries) {
            answer.push_back(bigger[smallestFrequency(q)]);
        }
        return answer;
    }
};
