#include <algorithm>
#include <numeric>
#include <sstream>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rankDocuments(vector<string>& documents, vector<string>& keywords) {
        unordered_set<string> wanted(keywords.begin(), keywords.end());
        int n = documents.size();
        vector<int> scores(n, 0);
        for (int i = 0; i < n; i++) {
            istringstream words(documents[i]);
            string word;
            while (words >> word) {
                if (wanted.count(word)) scores[i]++;
            }
        }
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        // highest score first, lowest index first on ties
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return a < b;
        });
        return order;
    }
};
