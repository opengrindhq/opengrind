#include <algorithm>
#include <numeric>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rankDocuments(vector<string>& documents, vector<string>& keywords) {
        int n = documents.size();
        vector<int> scores(n, 0);
        for (int i = 0; i < n; i++) {
            istringstream doc(documents[i]);
            vector<string> words;
            string word;
            while (doc >> word) words.push_back(word);
            for (const string& keyword : keywords) {
                int found = count(words.begin(), words.end(), keyword);  // reads every word of the document
                scores[i] += found;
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
