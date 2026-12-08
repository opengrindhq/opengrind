#include <queue>
#include <string>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMutation(string startGene, string endGene, vector<string>& bank) {
        if (startGene == endGene) return 0;
        unordered_set<string> genes(bank.begin(), bank.end());
        unordered_set<string> seen = {startGene};
        queue<pair<string, int>> frontier;
        frontier.push({startGene, 0});
        const string letters = "ACGT";
        while (!frontier.empty()) {
            pair<string, int> current = frontier.front();
            frontier.pop();
            const string& gene = current.first;
            int steps = current.second;
            for (size_t i = 0; i < gene.size(); i++) {
                for (char letter : letters) {
                    if (letter == gene[i]) continue;
                    string next = gene;
                    next[i] = letter;
                    if (!genes.count(next) || seen.count(next)) continue;
                    if (next == endGene) return steps + 1;
                    seen.insert(next);
                    frontier.push({next, steps + 1});
                }
            }
        }
        return -1;
    }
};
