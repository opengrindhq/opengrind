#include <array>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkConstraints(vector<string>& constraints) {
        const int zero = 26, scale = 30;
        vector<array<int, 3>> edges;
        for (const string& text : constraints) {
            istringstream in(text);
            string left, op, right;
            in >> left >> op >> right;
            int x = left[0] - 'a';
            int y = zero, k = 0;
            if (right[0] >= 'a' && right[0] <= 'z') {
                y = right[0] - 'a';
            } else {
                k = stoi(right);
            }
            int a, b, c;
            bool strict;
            if (op == "<") { a = x; b = y; c = k; strict = true; }
            else if (op == "<=") { a = x; b = y; c = k; strict = false; }
            else if (op == ">") { a = y; b = x; c = -k; strict = true; }
            else { a = y; b = x; c = -k; strict = false; }
            edges.push_back({b, a, scale * c - (strict ? 1 : 0)});
        }
        vector<int> dist(27, 0);
        for (int passesDone = 0; passesDone < 28; passesDone++) {
            bool changed = false;
            for (const auto& e : edges) {
                int most = dist[e[0]] + e[2];
                if (most < dist[e[1]]) {
                    dist[e[1]] = most;
                    changed = true;
                }
            }
            if (!changed) return true;
        }
        return false;
    }
};
