#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findArticulationPoints(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& edge : edges) {
            adj[edge[0]].push_back(edge[1]);
            adj[edge[1]].push_back(edge[0]);
        }
        size_t before = findPieces(n, adj, -1).size();
        vector<int> result;
        for (int v = 0; v < n; v++) {
            vector<vector<int>> pieces = findPieces(n, adj, v);
            if (pieces.size() > before) result.push_back(v);
        }
        if (result.empty()) result.push_back(-1);
        return result;
    }

private:
    vector<vector<int>> findPieces(int n, const vector<vector<int>>& adj, int removed) {
        set<int> left;  // vertices in no piece yet
        for (int v = 0; v < n; v++) left.insert(v);
        left.erase(removed);  // -1 removes nothing
        vector<vector<int>> found;
        while (!left.empty()) {
            vector<int> piece = {*left.begin()};
            left.erase(left.begin());
            for (size_t i = 0; i < piece.size(); i++) {  // piece grows as it is read
                int here = piece[i];
                for (int to : adj[here]) {
                    if (left.erase(to)) piece.push_back(to);
                }
            }
            found.push_back(piece);
        }
        return found;
    }
};
