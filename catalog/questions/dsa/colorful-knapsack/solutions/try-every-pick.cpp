class Solution {
public:
    int fillKnapsack(int m, int capacity, vector<int>& weights, vector<int>& colors) {
        vector<vector<int>> groups(m);
        for (size_t i = 0; i < weights.size(); i++) {
            groups[colors[i] - 1].push_back(weights[i]);
        }
        return smallestRoom(groups, 0, capacity);
    }

private:
    // The smallest room left once one stone of every color from this one on is picked, or -1 if none fits.
    int smallestRoom(const vector<vector<int>>& groups, int color, int room) {
        if (color == (int)groups.size()) return room;
        int smallest = -1;
        for (int w : groups[color]) {
            if (w > room) continue;
            int left = smallestRoom(groups, color + 1, room - w);
            if (left != -1 && (smallest == -1 || left < smallest)) smallest = left;
        }
        return smallest;
    }
};
