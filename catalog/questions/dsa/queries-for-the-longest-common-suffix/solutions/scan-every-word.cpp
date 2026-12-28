#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stringIndices(vector<string>& wordsContainer, vector<string>& wordsQuery) {
        vector<int> answers;
        for (const string& query : wordsQuery) {
            int bestIndex = -1, bestShared = -1, bestLength = 0;
            for (int index = 0; index < (int)wordsContainer.size(); index++) {
                const string& word = wordsContainer[index];
                int length = word.size(), shared = 0;
                while (shared < length && shared < (int)query.size()
                       && word[length - 1 - shared] == query[query.size() - 1 - shared]) {
                    shared++;
                }
                if (shared > bestShared || (shared == bestShared && length < bestLength)) {
                    bestIndex = index;
                    bestShared = shared;
                    bestLength = length;
                }
            }
            answers.push_back(bestIndex);
        }
        return answers;
    }
};
