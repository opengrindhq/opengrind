def result_array(nums: list[int]) -> list[int]:
    # Each value is swapped for its position among the distinct values, so a Fenwick tree can index it.
    ranks = {v: i + 1 for i, v in enumerate(sorted(set(nums)))}
    size = len(ranks)

    def add(tree, block):
        while block <= size:
            tree[block] += 1
            block += block & -block

    def count_upto(tree, block):
        total = 0
        while block > 0:
            total += tree[block]
            block -= block & -block
        return total

    arr1, arr2 = [nums[0]], [nums[1]]
    tree1, tree2 = [0] * (size + 1), [0] * (size + 1)
    add(tree1, ranks[nums[0]])
    add(tree2, ranks[nums[1]])
    for i in range(2, len(nums)):
        x = nums[i]
        r = ranks[x]
        upto1 = count_upto(tree1, r)  # values in arr1 at or below x
        upto2 = count_upto(tree2, r)
        big1 = len(arr1) - upto1
        big2 = len(arr2) - upto2
        if big1 > big2 or (big1 == big2 and len(arr1) <= len(arr2)):
            arr1.append(x)
            add(tree1, r)
        else:
            arr2.append(x)
            add(tree2, r)
    return arr1 + arr2
