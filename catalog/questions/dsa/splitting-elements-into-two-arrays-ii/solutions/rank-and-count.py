def result_array(nums: list[int]) -> list[int]:
    # Each value is swapped for its position among the distinct values, so a Fenwick tree can index it.
    ranks = {v: i + 1 for i, v in enumerate(sorted(set(nums)))}
    size = len(ranks)

    def add(tree, i):
        while i <= size:
            tree[i] += 1
            i += i & -i

    def count_upto(tree, i):
        total = 0
        while i > 0:
            total += tree[i]
            i -= i & -i
        return total

    arr1, arr2 = [nums[0]], [nums[1]]
    tree1, tree2 = [0] * (size + 1), [0] * (size + 1)
    add(tree1, ranks[nums[0]])
    add(tree2, ranks[nums[1]])
    for x in nums[2:]:
        r = ranks[x]
        big1 = len(arr1) - count_upto(tree1, r)
        big2 = len(arr2) - count_upto(tree2, r)
        if big1 > big2 or (big1 == big2 and len(arr1) <= len(arr2)):
            arr1.append(x)
            add(tree1, r)
        else:
            arr2.append(x)
            add(tree2, r)
    return arr1 + arr2
