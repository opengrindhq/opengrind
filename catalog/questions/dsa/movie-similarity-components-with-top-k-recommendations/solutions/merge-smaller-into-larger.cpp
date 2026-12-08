#include <queue>
#include <utility>
#include <vector>
using namespace std;

class RecommendationIndex {
public:
    RecommendationIndex(vector<int>& ratings) {
        int n = ratings.size();
        parent.resize(n);
        heaps.resize(n);
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            heaps[i].push({ratings[i], -i});
        }
    }

    bool addSimilarity(int a, int b) {
        int ra = find(a), rb = find(b);
        if (ra == rb) return false;
        if (heaps[ra].size() < heaps[rb].size()) swap(ra, rb);
        while (!heaps[rb].empty()) {
            heaps[ra].push(heaps[rb].top());
            heaps[rb].pop();
        }
        parent[rb] = ra;
        return true;
    }

    vector<int> recommend(int movie, int k) {
        priority_queue<pair<int, int>>& heap = heaps[find(movie)];
        vector<pair<int, int>> taken;
        vector<int> result;
        while (!heap.empty() && (int)result.size() < k) {
            pair<int, int> item = heap.top();
            heap.pop();
            taken.push_back(item);
            if (-item.second != movie) result.push_back(-item.second);
        }
        for (auto& item : taken) heap.push(item);
        return result;
    }

private:
    vector<int> parent;
    vector<priority_queue<pair<int, int>>> heaps;

    int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
