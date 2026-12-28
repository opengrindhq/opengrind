#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stringIndices(vector<string>& wordsContainer, vector<string>& wordsQuery) {
        array<int, 26> none;
        none.fill(-1);
        vector<array<int, 26>> children(1, none);
        vector<int> best(1, -1);
        auto offer = [&](int node, int index) {
            // Words arrive in index order, so a tie on length keeps the earlier word.
            if (best[node] == -1 || wordsContainer[index].size() < wordsContainer[best[node]].size())
                best[node] = index;
        };
        for (int index = 0; index < (int)wordsContainer.size(); index++) {
            const string& word = wordsContainer[index];
            int node = 0;
            offer(node, index);
            for (int p = (int)word.size() - 1; p >= 0; p--) {
                int c = word[p] - 'a';
                if (children[node][c] == -1) {
                    children[node][c] = (int)children.size();
                    children.push_back(none);
                    best.push_back(-1);
                }
                node = children[node][c];
                offer(node, index);
            }
        }
        vector<int> answers;
        for (const string& query : wordsQuery) {
            int deepest = 0;
            for (int p = (int)query.size() - 1; p >= 0; p--) {
                int child = children[deepest][query[p] - 'a'];
                if (child == -1) break;
                deepest = child;
            }
            answers.push_back(best[deepest]);
        }
        return answers;
    }
};
