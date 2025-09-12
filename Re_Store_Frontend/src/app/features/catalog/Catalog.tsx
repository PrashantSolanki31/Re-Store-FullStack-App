import { useEffect, useState } from "react";
import ProductList from "./ProductList";
import type { Product } from "../../models/product";

function Catalog() {
  const [products, setProduct] = useState<Product[]>([]);

  useEffect(() => {
    fetch("https://localhost:7195/api/Products")
      .then((response) => response.json())
      .then((data) => setProduct(data));
  }, []);
  return (
    <>
      <ProductList products={products} />
    </>
  );
}
export default Catalog;
