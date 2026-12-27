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
            // Each group keeps a heap of (rating, -movie). The largest entry is in front: the best movie.
            heaps[i].push({ratings[i], -i});
        }
    }

    bool addSimilarity(int a, int b) {
        int large = find(a), small = find(b);
        if (large == small) return false;
        if (heaps[large].size() < heaps[small].size()) swap(large, small);
        while (!heaps[small].empty()) {
            heaps[large].push(heaps[small].top());
            heaps[small].pop();
        }
        parent[small] = large;
        return true;
    }

    vector<int> recommend(int movie, int k) {
        priority_queue<pair<int, int>>& heap = heaps[find(movie)];
        vector<pair<int, int>> taken;
        vector<int> result;
        while (!heap.empty() && (int)result.size() < k) {
            pair<int, int> front = heap.top();
            heap.pop();
            taken.push_back(front);
            int other = -front.second;
            if (other != movie) result.push_back(other);
        }
        // Put every entry back, so later queries see the whole group.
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
