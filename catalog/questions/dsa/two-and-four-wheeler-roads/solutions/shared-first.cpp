#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRemovableRoads(int n, vector<vector<int>>& roads) {
        vector<int> shared(n + 1), two(n + 1), four(n + 1);
        iota(shared.begin(), shared.end(), 0);
        iota(two.begin(), two.end(), 0);
        iota(four.begin(), four.end(), 0);
        for (auto& r : roads) {
            int x = r[0], y = r[1], z = r[2];
            if (z == 3) unite(shared, x, y);
            if (z != 2) unite(two, x, y);
            if (z != 1) unite(four, x, y);
        }
        if (countGroups(two, n) > 1 || countGroups(four, n) > 1) return -1;
        int tree = n - 1;  // roads that link all n cities for one kind of vehicle
        int apart = countGroups(shared, n);  // groups the type 3 roads leave
        int both = n - apart;  // type 3 roads that serve both kinds
        int kept = tree + tree - both;
        return (int)roads.size() - kept;
    }

private:
    int findRoot(vector<int>& p, int city) {
        while (p[city] != city) {
            p[city] = p[p[city]];
            city = p[city];
        }
        return city;
    }
    void unite(vector<int>& p, int a, int b) {
        p[findRoot(p, a)] = findRoot(p, b);
    }
    int countGroups(vector<int>& p, int n) {
        int c = 0;
        for (int i = 1; i <= n; i++) if (findRoot(p, i) == i) c++;
        return c;
    }
};
