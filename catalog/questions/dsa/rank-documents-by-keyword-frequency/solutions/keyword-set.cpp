#include <algorithm>
#include <sstream>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rankDocuments(vector<string>& documents, vector<string>& keywords) {
        unordered_set<string> wanted(keywords.begin(), keywords.end());
        vector<int> scores(documents.size(), 0);
        for (size_t i = 0; i < documents.size(); i++) {
            istringstream words(documents[i]);
            string word;
            while (words >> word) {
                if (wanted.count(word)) scores[i]++;
            }
        }
        vector<int> order(documents.size());
        for (size_t i = 0; i < order.size(); i++) order[i] = (int)i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return a < b;
        });
        return order;
    }
};
