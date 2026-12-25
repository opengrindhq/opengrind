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
        vector<int> answer;
        for (const string& query : queries) {
            int fQuery = smallestFrequency(query);
            int biggerWords = 0;  // words whose count is strictly bigger than the query's
            for (const string& word : words) {
                int fWord = smallestFrequency(word);
                if (fWord > fQuery) {
                    biggerWords++;
                }
            }
            answer.push_back(biggerWords);
        }
        return answer;
    }
};
